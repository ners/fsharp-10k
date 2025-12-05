namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo722 =
    | Foo of Foo721
    | Bar

[<RequireQualifiedAccess>]
module Foo722 =
    let foo: Foo722 = Foo722.Foo Foo721.foo

    let tryGetFoo (foo: Foo722) : Foo721 option =
        match foo with
        | Foo722.Foo foo -> Some foo
        | Foo722.Bar -> None
