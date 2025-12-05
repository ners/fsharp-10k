namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo934 =
    | Foo of Foo933
    | Bar

[<RequireQualifiedAccess>]
module Foo934 =
    let foo: Foo934 = Foo934.Foo Foo933.foo

    let tryGetFoo (foo: Foo934) : Foo933 option =
        match foo with
        | Foo934.Foo foo -> Some foo
        | Foo934.Bar -> None
