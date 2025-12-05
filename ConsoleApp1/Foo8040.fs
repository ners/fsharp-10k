namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8040 =
    | Foo of Foo8039
    | Bar

[<RequireQualifiedAccess>]
module Foo8040 =
    let foo: Foo8040 = Foo8040.Foo Foo8039.foo

    let tryGetFoo (foo: Foo8040) : Foo8039 option =
        match foo with
        | Foo8040.Foo foo -> Some foo
        | Foo8040.Bar -> None
