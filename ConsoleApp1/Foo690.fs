namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo690 =
    | Foo of Foo689
    | Bar

[<RequireQualifiedAccess>]
module Foo690 =
    let foo: Foo690 = Foo690.Foo Foo689.foo

    let tryGetFoo (foo: Foo690) : Foo689 option =
        match foo with
        | Foo690.Foo foo -> Some foo
        | Foo690.Bar -> None
