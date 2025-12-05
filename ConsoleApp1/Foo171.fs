namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo171 =
    | Foo of Foo170
    | Bar

[<RequireQualifiedAccess>]
module Foo171 =
    let foo: Foo171 = Foo171.Foo Foo170.foo

    let tryGetFoo (foo: Foo171) : Foo170 option =
        match foo with
        | Foo171.Foo foo -> Some foo
        | Foo171.Bar -> None
