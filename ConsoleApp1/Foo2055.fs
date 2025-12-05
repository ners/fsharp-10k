namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2055 =
    | Foo of Foo2054
    | Bar

[<RequireQualifiedAccess>]
module Foo2055 =
    let foo: Foo2055 = Foo2055.Foo Foo2054.foo

    let tryGetFoo (foo: Foo2055) : Foo2054 option =
        match foo with
        | Foo2055.Foo foo -> Some foo
        | Foo2055.Bar -> None
