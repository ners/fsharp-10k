namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8773 = Foo of Foo8772 | Bar

[<RequireQualifiedAccess>]
module Foo8773 =
    let foo: Foo8773 = Foo8773.Foo Foo8772.foo
