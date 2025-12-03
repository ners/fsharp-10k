namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8250 = Foo of Foo8249 | Bar

[<RequireQualifiedAccess>]
module Foo8250 =
    let foo: Foo8250 = Foo8250.Foo Foo8249.foo
