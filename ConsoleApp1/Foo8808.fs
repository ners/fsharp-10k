namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8808 =
    | Foo of Foo8807
    | Bar

[<RequireQualifiedAccess>]
module Foo8808 =
    let foo: Foo8808 = Foo8808.Foo Foo8807.foo

    let tryGetFoo (foo: Foo8808) : Foo8807 option =
        match foo with
        | Foo8808.Foo foo -> Some foo
        | Foo8808.Bar -> None
