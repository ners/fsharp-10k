namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9683 =
    | Foo of Foo9682
    | Bar

[<RequireQualifiedAccess>]
module Foo9683 =
    let foo: Foo9683 = Foo9683.Foo Foo9682.foo

    let tryGetFoo (foo: Foo9683) : Foo9682 option =
        match foo with
        | Foo9683.Foo foo -> Some foo
        | Foo9683.Bar -> None
