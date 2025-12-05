namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6595 =
    | Foo of Foo6594
    | Bar

[<RequireQualifiedAccess>]
module Foo6595 =
    let foo: Foo6595 = Foo6595.Foo Foo6594.foo

    let tryGetFoo (foo: Foo6595) : Foo6594 option =
        match foo with
        | Foo6595.Foo foo -> Some foo
        | Foo6595.Bar -> None
