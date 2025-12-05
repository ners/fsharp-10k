namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8590 =
    | Foo of Foo8589
    | Bar

[<RequireQualifiedAccess>]
module Foo8590 =
    let foo: Foo8590 = Foo8590.Foo Foo8589.foo

    let tryGetFoo (foo: Foo8590) : Foo8589 option =
        match foo with
        | Foo8590.Foo foo -> Some foo
        | Foo8590.Bar -> None
