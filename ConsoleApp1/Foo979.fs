namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo979 =
    | Foo of Foo978
    | Bar

[<RequireQualifiedAccess>]
module Foo979 =
    let foo: Foo979 = Foo979.Foo Foo978.foo

    let tryGetFoo (foo: Foo979) : Foo978 option =
        match foo with
        | Foo979.Foo foo -> Some foo
        | Foo979.Bar -> None
