namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8675 =
    | Foo of Foo8674
    | Bar

[<RequireQualifiedAccess>]
module Foo8675 =
    let foo: Foo8675 = Foo8675.Foo Foo8674.foo

    let tryGetFoo (foo: Foo8675) : Foo8674 option =
        match foo with
        | Foo8675.Foo foo -> Some foo
        | Foo8675.Bar -> None
