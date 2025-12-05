namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo178 =
    | Foo of Foo177
    | Bar

[<RequireQualifiedAccess>]
module Foo178 =
    let foo: Foo178 = Foo178.Foo Foo177.foo

    let tryGetFoo (foo: Foo178) : Foo177 option =
        match foo with
        | Foo178.Foo foo -> Some foo
        | Foo178.Bar -> None
