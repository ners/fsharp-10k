namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo825 =
    | Foo of Foo824
    | Bar

[<RequireQualifiedAccess>]
module Foo825 =
    let foo: Foo825 = Foo825.Foo Foo824.foo

    let tryGetFoo (foo: Foo825) : Foo824 option =
        match foo with
        | Foo825.Foo foo -> Some foo
        | Foo825.Bar -> None
