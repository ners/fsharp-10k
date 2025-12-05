namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8589 =
    | Foo of Foo8588
    | Bar

[<RequireQualifiedAccess>]
module Foo8589 =
    let foo: Foo8589 = Foo8589.Foo Foo8588.foo

    let tryGetFoo (foo: Foo8589) : Foo8588 option =
        match foo with
        | Foo8589.Foo foo -> Some foo
        | Foo8589.Bar -> None
