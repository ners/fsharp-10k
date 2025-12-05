namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9960 =
    | Foo of Foo9959
    | Bar

[<RequireQualifiedAccess>]
module Foo9960 =
    let foo: Foo9960 = Foo9960.Foo Foo9959.foo

    let tryGetFoo (foo: Foo9960) : Foo9959 option =
        match foo with
        | Foo9960.Foo foo -> Some foo
        | Foo9960.Bar -> None
