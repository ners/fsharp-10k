namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo179 =
    | Foo of Foo178
    | Bar

[<RequireQualifiedAccess>]
module Foo179 =
    let foo: Foo179 = Foo179.Foo Foo178.foo

    let tryGetFoo (foo: Foo179) : Foo178 option =
        match foo with
        | Foo179.Foo foo -> Some foo
        | Foo179.Bar -> None
