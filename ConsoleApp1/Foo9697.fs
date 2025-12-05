namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9697 =
    | Foo of Foo9696
    | Bar

[<RequireQualifiedAccess>]
module Foo9697 =
    let foo: Foo9697 = Foo9697.Foo Foo9696.foo

    let tryGetFoo (foo: Foo9697) : Foo9696 option =
        match foo with
        | Foo9697.Foo foo -> Some foo
        | Foo9697.Bar -> None
