namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo933 =
    | Foo of Foo932
    | Bar

[<RequireQualifiedAccess>]
module Foo933 =
    let foo: Foo933 = Foo933.Foo Foo932.foo

    let tryGetFoo (foo: Foo933) : Foo932 option =
        match foo with
        | Foo933.Foo foo -> Some foo
        | Foo933.Bar -> None
