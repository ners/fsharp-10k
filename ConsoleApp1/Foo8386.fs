namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8386 =
    | Foo of Foo8385
    | Bar

[<RequireQualifiedAccess>]
module Foo8386 =
    let foo: Foo8386 = Foo8386.Foo Foo8385.foo

    let tryGetFoo (foo: Foo8386) : Foo8385 option =
        match foo with
        | Foo8386.Foo foo -> Some foo
        | Foo8386.Bar -> None
