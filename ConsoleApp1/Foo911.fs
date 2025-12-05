namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo911 =
    | Foo of Foo910
    | Bar

[<RequireQualifiedAccess>]
module Foo911 =
    let foo: Foo911 = Foo911.Foo Foo910.foo

    let tryGetFoo (foo: Foo911) : Foo910 option =
        match foo with
        | Foo911.Foo foo -> Some foo
        | Foo911.Bar -> None
