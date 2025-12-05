namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9979 =
    | Foo of Foo9978
    | Bar

[<RequireQualifiedAccess>]
module Foo9979 =
    let foo: Foo9979 = Foo9979.Foo Foo9978.foo

    let tryGetFoo (foo: Foo9979) : Foo9978 option =
        match foo with
        | Foo9979.Foo foo -> Some foo
        | Foo9979.Bar -> None
