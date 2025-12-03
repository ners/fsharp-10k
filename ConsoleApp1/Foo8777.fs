namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8777 = Foo of Foo8776 | Bar

[<RequireQualifiedAccess>]
module Foo8777 =
    let foo: Foo8777 = Foo8777.Foo Foo8776.foo
