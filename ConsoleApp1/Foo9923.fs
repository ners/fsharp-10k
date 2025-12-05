namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9923 =
    | Foo of Foo9922
    | Bar

[<RequireQualifiedAccess>]
module Foo9923 =
    let foo: Foo9923 = Foo9923.Foo Foo9922.foo

    let tryGetFoo (foo: Foo9923) : Foo9922 option =
        match foo with
        | Foo9923.Foo foo -> Some foo
        | Foo9923.Bar -> None
