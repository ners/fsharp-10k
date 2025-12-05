namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo151 =
    | Foo of Foo150
    | Bar

[<RequireQualifiedAccess>]
module Foo151 =
    let foo: Foo151 = Foo151.Foo Foo150.foo

    let tryGetFoo (foo: Foo151) : Foo150 option =
        match foo with
        | Foo151.Foo foo -> Some foo
        | Foo151.Bar -> None
