namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9835 =
    | Foo of Foo9834
    | Bar

[<RequireQualifiedAccess>]
module Foo9835 =
    let foo: Foo9835 = Foo9835.Foo Foo9834.foo

    let tryGetFoo (foo: Foo9835) : Foo9834 option =
        match foo with
        | Foo9835.Foo foo -> Some foo
        | Foo9835.Bar -> None
