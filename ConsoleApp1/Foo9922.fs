namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9922 =
    | Foo of Foo9921
    | Bar

[<RequireQualifiedAccess>]
module Foo9922 =
    let foo: Foo9922 = Foo9922.Foo Foo9921.foo

    let tryGetFoo (foo: Foo9922) : Foo9921 option =
        match foo with
        | Foo9922.Foo foo -> Some foo
        | Foo9922.Bar -> None
