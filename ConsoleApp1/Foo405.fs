namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo405 = Foo of Foo404 | Bar

[<RequireQualifiedAccess>]
module Foo405 =
    let foo: Foo405 = Foo405.Foo Foo404.foo
