namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8741 =
    | Foo of Foo8740
    | Bar

[<RequireQualifiedAccess>]
module Foo8741 =
    let foo: Foo8741 = Foo8741.Foo Foo8740.foo

    let tryGetFoo (foo: Foo8741) : Foo8740 option =
        match foo with
        | Foo8741.Foo foo -> Some foo
        | Foo8741.Bar -> None
