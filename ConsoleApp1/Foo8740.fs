namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8740 =
    | Foo of Foo8739
    | Bar

[<RequireQualifiedAccess>]
module Foo8740 =
    let foo: Foo8740 = Foo8740.Foo Foo8739.foo

    let tryGetFoo (foo: Foo8740) : Foo8739 option =
        match foo with
        | Foo8740.Foo foo -> Some foo
        | Foo8740.Bar -> None
