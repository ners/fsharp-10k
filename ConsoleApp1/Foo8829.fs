namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8829 =
    | Foo of Foo8828
    | Bar

[<RequireQualifiedAccess>]
module Foo8829 =
    let foo: Foo8829 = Foo8829.Foo Foo8828.foo

    let tryGetFoo (foo: Foo8829) : Foo8828 option =
        match foo with
        | Foo8829.Foo foo -> Some foo
        | Foo8829.Bar -> None
