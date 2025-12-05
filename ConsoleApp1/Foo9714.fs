namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9714 =
    | Foo of Foo9713
    | Bar

[<RequireQualifiedAccess>]
module Foo9714 =
    let foo: Foo9714 = Foo9714.Foo Foo9713.foo

    let tryGetFoo (foo: Foo9714) : Foo9713 option =
        match foo with
        | Foo9714.Foo foo -> Some foo
        | Foo9714.Bar -> None
