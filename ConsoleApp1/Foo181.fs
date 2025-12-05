namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo181 =
    | Foo of Foo180
    | Bar

[<RequireQualifiedAccess>]
module Foo181 =
    let foo: Foo181 = Foo181.Foo Foo180.foo

    let tryGetFoo (foo: Foo181) : Foo180 option =
        match foo with
        | Foo181.Foo foo -> Some foo
        | Foo181.Bar -> None
