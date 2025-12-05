namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9867 =
    | Foo of Foo9866
    | Bar

[<RequireQualifiedAccess>]
module Foo9867 =
    let foo: Foo9867 = Foo9867.Foo Foo9866.foo

    let tryGetFoo (foo: Foo9867) : Foo9866 option =
        match foo with
        | Foo9867.Foo foo -> Some foo
        | Foo9867.Bar -> None
