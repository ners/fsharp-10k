namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9937 =
    | Foo of Foo9936
    | Bar

[<RequireQualifiedAccess>]
module Foo9937 =
    let foo: Foo9937 = Foo9937.Foo Foo9936.foo

    let tryGetFoo (foo: Foo9937) : Foo9936 option =
        match foo with
        | Foo9937.Foo foo -> Some foo
        | Foo9937.Bar -> None
