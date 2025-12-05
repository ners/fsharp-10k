namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8397 =
    | Foo of Foo8396
    | Bar

[<RequireQualifiedAccess>]
module Foo8397 =
    let foo: Foo8397 = Foo8397.Foo Foo8396.foo

    let tryGetFoo (foo: Foo8397) : Foo8396 option =
        match foo with
        | Foo8397.Foo foo -> Some foo
        | Foo8397.Bar -> None
