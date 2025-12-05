namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo910 =
    | Foo of Foo909
    | Bar

[<RequireQualifiedAccess>]
module Foo910 =
    let foo: Foo910 = Foo910.Foo Foo909.foo

    let tryGetFoo (foo: Foo910) : Foo909 option =
        match foo with
        | Foo910.Foo foo -> Some foo
        | Foo910.Bar -> None
