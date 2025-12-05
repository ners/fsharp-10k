namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8784 =
    | Foo of Foo8783
    | Bar

[<RequireQualifiedAccess>]
module Foo8784 =
    let foo: Foo8784 = Foo8784.Foo Foo8783.foo

    let tryGetFoo (foo: Foo8784) : Foo8783 option =
        match foo with
        | Foo8784.Foo foo -> Some foo
        | Foo8784.Bar -> None
