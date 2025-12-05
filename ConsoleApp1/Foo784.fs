namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo784 =
    | Foo of Foo783
    | Bar

[<RequireQualifiedAccess>]
module Foo784 =
    let foo: Foo784 = Foo784.Foo Foo783.foo

    let tryGetFoo (foo: Foo784) : Foo783 option =
        match foo with
        | Foo784.Foo foo -> Some foo
        | Foo784.Bar -> None
