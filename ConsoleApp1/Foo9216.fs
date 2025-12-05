namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9216 =
    | Foo of Foo9215
    | Bar

[<RequireQualifiedAccess>]
module Foo9216 =
    let foo: Foo9216 = Foo9216.Foo Foo9215.foo

    let tryGetFoo (foo: Foo9216) : Foo9215 option =
        match foo with
        | Foo9216.Foo foo -> Some foo
        | Foo9216.Bar -> None
