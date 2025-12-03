namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6246 = Foo of Foo6245 | Bar

[<RequireQualifiedAccess>]
module Foo6246 =
    let foo: Foo6246 = Foo6246.Foo Foo6245.foo
