namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo772 =
    | Foo of Foo771
    | Bar

[<RequireQualifiedAccess>]
module Foo772 =
    let foo: Foo772 = Foo772.Foo Foo771.foo

    let tryGetFoo (foo: Foo772) : Foo771 option =
        match foo with
        | Foo772.Foo foo -> Some foo
        | Foo772.Bar -> None
