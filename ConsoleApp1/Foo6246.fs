namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6246 =
    | Foo of Foo6245
    | Bar

[<RequireQualifiedAccess>]
module Foo6246 =
    let foo: Foo6246 = Foo6246.Foo Foo6245.foo

    let tryGetFoo (foo: Foo6246) : Foo6245 option =
        match foo with
        | Foo6246.Foo foo -> Some foo
        | Foo6246.Bar -> None
