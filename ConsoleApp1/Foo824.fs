namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo824 =
    | Foo of Foo823
    | Bar

[<RequireQualifiedAccess>]
module Foo824 =
    let foo: Foo824 = Foo824.Foo Foo823.foo

    let tryGetFoo (foo: Foo824) : Foo823 option =
        match foo with
        | Foo824.Foo foo -> Some foo
        | Foo824.Bar -> None
