namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8828 =
    | Foo of Foo8827
    | Bar

[<RequireQualifiedAccess>]
module Foo8828 =
    let foo: Foo8828 = Foo8828.Foo Foo8827.foo

    let tryGetFoo (foo: Foo8828) : Foo8827 option =
        match foo with
        | Foo8828.Foo foo -> Some foo
        | Foo8828.Bar -> None
