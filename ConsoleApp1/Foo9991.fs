namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9991 =
    | Foo of Foo9990
    | Bar

[<RequireQualifiedAccess>]
module Foo9991 =
    let foo: Foo9991 = Foo9991.Foo Foo9990.foo

    let tryGetFoo (foo: Foo9991) : Foo9990 option =
        match foo with
        | Foo9991.Foo foo -> Some foo
        | Foo9991.Bar -> None
