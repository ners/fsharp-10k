namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6596 =
    | Foo of Foo6595
    | Bar

[<RequireQualifiedAccess>]
module Foo6596 =
    let foo: Foo6596 = Foo6596.Foo Foo6595.foo

    let tryGetFoo (foo: Foo6596) : Foo6595 option =
        match foo with
        | Foo6596.Foo foo -> Some foo
        | Foo6596.Bar -> None
