namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8827 =
    | Foo of Foo8826
    | Bar

[<RequireQualifiedAccess>]
module Foo8827 =
    let foo: Foo8827 = Foo8827.Foo Foo8826.foo

    let tryGetFoo (foo: Foo8827) : Foo8826 option =
        match foo with
        | Foo8827.Foo foo -> Some foo
        | Foo8827.Bar -> None
