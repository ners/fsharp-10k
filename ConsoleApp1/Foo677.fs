namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo677 =
    | Foo of Foo676
    | Bar

[<RequireQualifiedAccess>]
module Foo677 =
    let foo: Foo677 = Foo677.Foo Foo676.foo

    let tryGetFoo (foo: Foo677) : Foo676 option =
        match foo with
        | Foo677.Foo foo -> Some foo
        | Foo677.Bar -> None
