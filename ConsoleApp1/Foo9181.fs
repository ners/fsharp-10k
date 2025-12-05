namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9181 =
    | Foo of Foo9180
    | Bar

[<RequireQualifiedAccess>]
module Foo9181 =
    let foo: Foo9181 = Foo9181.Foo Foo9180.foo

    let tryGetFoo (foo: Foo9181) : Foo9180 option =
        match foo with
        | Foo9181.Foo foo -> Some foo
        | Foo9181.Bar -> None
