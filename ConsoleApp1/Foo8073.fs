namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8073 = Foo of Foo8072 | Bar

[<RequireQualifiedAccess>]
module Foo8073 =
    let foo: Foo8073 = Foo8073.Foo Foo8072.foo
