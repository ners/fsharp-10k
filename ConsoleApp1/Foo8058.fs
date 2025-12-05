namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8058 =
    | Foo of Foo8057
    | Bar

[<RequireQualifiedAccess>]
module Foo8058 =
    let foo: Foo8058 = Foo8058.Foo Foo8057.foo

    let tryGetFoo (foo: Foo8058) : Foo8057 option =
        match foo with
        | Foo8058.Foo foo -> Some foo
        | Foo8058.Bar -> None
