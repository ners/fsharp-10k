namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9590 =
    | Foo of Foo9589
    | Bar

[<RequireQualifiedAccess>]
module Foo9590 =
    let foo: Foo9590 = Foo9590.Foo Foo9589.foo

    let tryGetFoo (foo: Foo9590) : Foo9589 option =
        match foo with
        | Foo9590.Foo foo -> Some foo
        | Foo9590.Bar -> None
