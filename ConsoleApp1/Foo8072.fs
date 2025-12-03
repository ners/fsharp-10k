namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8072 = Foo of Foo8071 | Bar

[<RequireQualifiedAccess>]
module Foo8072 =
    let foo: Foo8072 = Foo8072.Foo Foo8071.foo
