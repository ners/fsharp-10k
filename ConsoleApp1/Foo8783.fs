namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8783 =
    | Foo of Foo8782
    | Bar

[<RequireQualifiedAccess>]
module Foo8783 =
    let foo: Foo8783 = Foo8783.Foo Foo8782.foo

    let tryGetFoo (foo: Foo8783) : Foo8782 option =
        match foo with
        | Foo8783.Foo foo -> Some foo
        | Foo8783.Bar -> None
