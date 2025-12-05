namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9076 =
    | Foo of Foo9075
    | Bar

[<RequireQualifiedAccess>]
module Foo9076 =
    let foo: Foo9076 = Foo9076.Foo Foo9075.foo

    let tryGetFoo (foo: Foo9076) : Foo9075 option =
        match foo with
        | Foo9076.Foo foo -> Some foo
        | Foo9076.Bar -> None
