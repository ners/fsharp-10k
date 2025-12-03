namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4759 = Foo of Foo4758 | Bar

[<RequireQualifiedAccess>]
module Foo4759 =
    let foo: Foo4759 = Foo4759.Foo Foo4758.foo
