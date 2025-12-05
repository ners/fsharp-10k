namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9273 =
    | Foo of Foo9272
    | Bar

[<RequireQualifiedAccess>]
module Foo9273 =
    let foo: Foo9273 = Foo9273.Foo Foo9272.foo

    let tryGetFoo (foo: Foo9273) : Foo9272 option =
        match foo with
        | Foo9273.Foo foo -> Some foo
        | Foo9273.Bar -> None
