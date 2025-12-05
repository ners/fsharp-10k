namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8198 =
    | Foo of Foo8197
    | Bar

[<RequireQualifiedAccess>]
module Foo8198 =
    let foo: Foo8198 = Foo8198.Foo Foo8197.foo

    let tryGetFoo (foo: Foo8198) : Foo8197 option =
        match foo with
        | Foo8198.Foo foo -> Some foo
        | Foo8198.Bar -> None
