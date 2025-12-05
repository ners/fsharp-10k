namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9412 =
    | Foo of Foo9411
    | Bar

[<RequireQualifiedAccess>]
module Foo9412 =
    let foo: Foo9412 = Foo9412.Foo Foo9411.foo

    let tryGetFoo (foo: Foo9412) : Foo9411 option =
        match foo with
        | Foo9412.Foo foo -> Some foo
        | Foo9412.Bar -> None
