namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8771 =
    | Foo of Foo8770
    | Bar

[<RequireQualifiedAccess>]
module Foo8771 =
    let foo: Foo8771 = Foo8771.Foo Foo8770.foo

    let tryGetFoo (foo: Foo8771) : Foo8770 option =
        match foo with
        | Foo8771.Foo foo -> Some foo
        | Foo8771.Bar -> None
